import React, { Component } from 'react';

import './Filter.css';
import './ColorsSheet.css'

export class Filter extends Component {
    constructor(props) {
        super(props);
        this.state = { value: '' };

        this.handleChange = this.handleChange.bind(this);
        this.handleSubmit = this.handleSubmit.bind(this);
    }

    handleChange(event) {
        this.setState({ value: event.target.value });
    }

    handleSubmit(event) {
        this.getFiltered();
    }

    async getFiltered() {
        const response = await fetch(`courses?subject=${this.state.value}`);
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        else {
            const data = await response.json();
            console.log(data);
        }
    }

    render() {
        return (
            <div className="filter_wrapper">
                <form onSubmit={this.handleSubmit}>
                    <button className="btn_flt_nav">Latest</button>
                    <button className="btn_flt_nav">Popular</button>
                        <input type="text" className="subject_input" value={this.state.value} onChange={this.handleChange} />
                   
                    <input type="submit" className="filter_button" value="Find" />
                </form>
            </div >
        )
    }
}