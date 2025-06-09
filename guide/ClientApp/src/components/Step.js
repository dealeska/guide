import React, { Component } from 'react';
import { Link } from 'react-router-dom'

export class Step extends Component {
    static displayName = Step.name;

    constructor(props) {
        super(props);
        this.state = {
            step: null,
            id: 0,
            text: '',
            courseId: 0,
            loading: true,
            isSubscribed: false,
            isAuthenticated: false,
            isAdmin: false,
            Reviews: false
        };
        this.handleDelete = this.handleDelete.bind(this);
        this.completeStep = this.completeStep.bind(this);
        this.handleChange = this.handleChange.bind(this);
    }

    componentDidMount() {
        if (window.sessionStorage.getItem('role')) {
            this.setState({ isAuthenticated: true, isAdmin: true })
        }
        this.state.id = this.props.match.params.id;
        this.state.courseId = this.props.location.courseId;
        this.state.isAuthenticated = this.props.location.isAuth;
        this.state.isSubscribed = this.props.location.isSubscribed;
        this.populateStepData();
        this.sendReview = this.sendReview.bind(this)
    }

    handleChange(event) {
        this.setState({ reviewText: event.target.value });
    }

    async populateStepData() {
        const response = await fetch(`courses/${this.state.courseId}/steps/${this.state.id}`, {
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')   
            }
        });
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        } else {
            const data = await response.json();
            if (data.reviews) {
                this.setState({ Reviews: true })
            }
            this.setState({ step: data, loading: false });
        }
    }

    async handleDelete(e) {
        e.preventDefault();
        let flag = await this.delete();
        this.setState({ loading: flag });
        this.props.history.push(`/course/${this.state.courseId}`);
    }

    async delete() {
        const response = await fetch(`courses/${this.state.courseId}/steps/${this.state.id}`, {
            method: 'Delete',
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        });
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        this.setState({ loading: false });
        return true;
    }

    async completeStep() {
        const response = await fetch(`courses/${this.state.courseId}/steps/${this.state.id}`, {
            method: 'OPTIONS',
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        })
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        this.props.history.push(`/course/${this.state.courseId}`)
        this.props.history.push({
            pathname: `/course/${this.state.courseId}/step/${this.state.id}`,
            courseId: this.state.courseId
        })
    }

    static renderCourseCard(step, obj) {
        return (
            <div className="card" style={{ "width": "100%" }}>
                <div className="card-body">
                    <h5 className="card-title">{step.header}</h5>
                    <p class="card-text">{step.description}</p>

                    {((!obj.state.isAuthenticated || obj.state.isAdmin) && obj.state.isSubscribed) ?
                        <div>
                            {!obj.state.step.isCompleted ?
                                <Link onClick={obj.completeStep} class="card-link">Complete</Link> : 
                                <p>Completed</p>
                            }
                        </div> : null
                    }
                    <Link to={`/course/${obj.state.courseId}`} class="card-link">Back to course</Link>

                </div>
                
            </div>
        )
    }

    static renderStepReviews(reviews) {
        return (
            <div>
                {reviews.map(review =>
                    <div className="card" style={{ "width": "100%" }}>
                        <div className="card-body">
                            <h5 className="card-title">{review.author.username}</h5>
                            <h6 className="card-subtitle mb-2 text-muted">Created: {new Date(review.dateCreation).toISOString().split('T')[0]}</h6>
                            <p className="card-text">{review.text}</p>
                        </div>
                    </div>
                )}
            </div>
        )
    }

    async sendReview() {
        const review = {
            text: this.state.reviewText
        }
        const response = await fetch(`courses/${this.state.courseId}/steps/${this.state.id}/reviews`, {
            method: 'PUT',
            body: JSON.stringify(review),
            headers: {
                "Content-Type": "application/json",
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        })
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        this.props.history.push(`/course/${this.state.courseId}`)
        this.props.history.push({
            pathname: `/course/${this.state.courseId}/step/${this.state.id}`,
            courseId: this.state.courseId
        })
    }

    render() {
        let contents = this.state.loading
            ? <p><em>Loading...</em></p>
            : Step.renderCourseCard(this.state.step, this);
        return (
            <div style={{ "padding": "0 245px" }}>
                <br />
                <br />
                <br />
                {contents}
                {this.state.isAuthenticated ?
                    <div class="card-body">
                        <Link className="btn_flt_nav float-right" onClick={this.handleDelete} >Delete step</Link>
                    </div>
                    : null}
                {(this.state.Reviews && !this.state.loading) ? Step.renderStepReviews(this.state.step.reviews) : null}
                <div className="card" style={{ "width": "100%" }}>
                    <div className="card-body">
                        <h5 className="card-title">Leave review!</h5>
                        <input type="text" maxlength="300" name="description" className="form-control" onChange={this.handleChange} id="inputDescription" placeholder="Interesting!" />
                    </div>
                    <div class="card-footer bg-transparent border-secondary">
                        <button className="btn_flt_nav float-right" onClick={this.sendReview}>Comment</button>
                    </div>
                </div>
            </div>
        )
    }
}