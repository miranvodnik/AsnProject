//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule exception-filter
	//

	[DataContract]
	public class	exception_filter : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule exception-filter
		public enum production_kind : ushort	// enumerated production(s) of syntax rule exception-filter
		{
			g_exception_filter_1 = 1,	// when '(' boolean-expression ')'

		};
		#endregion
		#region production markers associated with the syntax rule exception-filter

		// markers associated with production: exception-filter -> when '(' boolean-expression ')'

		public enum production_marker_1 : ushort
		{
			m_boolean_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule exception-filter

		// Constructor declaration(s) associated with production(s) of syntax rule exception-filter

		//
		// Constructor associated with the following production(s)
		// exception-filter -> when '(' boolean-expression ')'

		//

		public exception_filter (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._exception_filter_ID, (uint) production_kind.g_exception_filter_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_when = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_boolean_expression = p_boolean_expression;
			children[3] = m_rrb = p_token_2;
		}

		public exception_filter () { }

		// Copy constructor

		public exception_filter (exception_filter p_exception_filter) : base (p_exception_filter.id, p_exception_filter.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_exception_filter.appInfo;
			switch ((production_kind) p_exception_filter.kind)
			{
				case production_kind.g_exception_filter_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_when = (p_exception_filter.m_when != null) ? new SyntaxTreeToken (p_exception_filter.m_when) : null) != null) m_when.parent = this;
					if ((children [1] = m_lrb = (p_exception_filter.m_lrb != null) ? new SyntaxTreeToken (p_exception_filter.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_boolean_expression = (p_exception_filter.m_boolean_expression != null) ? new boolean_expression (p_exception_filter.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					if ((children [3] = m_rrb = (p_exception_filter.m_rrb != null) ? new SyntaxTreeToken (p_exception_filter.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "exception_filter" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new exception_filter (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_when?.Dispose ();
			m_lrb?.Dispose ();
			m_boolean_expression?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule exception-filter

		// Content changing function(s) associated with production(s) of syntax rule exception-filter

		//
		// Content changing function associated with following production(s)
		// exception-filter -> when '(' boolean-expression ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_exception_filter_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_when = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_boolean_expression = p_boolean_expression;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule exception-filter
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_when != null) && m_when.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_boolean_expression != null) && m_boolean_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule exception-filter

		//
		// emit production tree node associated with any production of syntax rule exception-filter
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_exception_filter_1:
					// emit syntax tree node associated with production
					// exception-filter: when '(' boolean-expression ')'

					s += m_when.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_boolean_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule exception-filter
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "exception_filter (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_exception_filter_1:
					// emit syntax tree node associated with production
					// exception-filter: when '(' boolean-expression ')'

					s += "when";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_boolean_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule exception-filter

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule exception-filter with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			exception_filter.production_kind kind = (exception_filter.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case exception_filter.production_kind.g_exception_filter_1:
					// traverse syntax tree node associated with production
					// exception-filter: when '(' boolean-expression ')'

						m_when.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_boolean_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_when?.reparent (this);
			m_lrb?.reparent (this);
			m_boolean_expression?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule exception-filter
		//

		public void _init ()
		{
			m_when = null;
			m_lrb = null;
			m_boolean_expression = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule exception-filter

		// counter of all nodes associated with syntax rule exception-filter
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule exception-filter
		[DataMember (Name = "m_when")] public SyntaxTreeToken m_when { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_boolean_expression")] public boolean_expression m_boolean_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule exception-filter

		// delegate function (callback) prototype associated with syntax rule exception-filter
		public delegate bool exception_filter_Callback (SyntaxTreeCallbackReason reason, exception_filter.production_kind kind, exception_filter p_exception_filter);

		// event associated with syntax rule exception-filter
		public event exception_filter_Callback exception_filter_Event;

		// event trigger associated with syntax rule exception-filter
		public bool Raise_exception_filter_Event (SyntaxTreeCallbackReason reason, exception_filter.production_kind kind, exception_filter p_exception_filter)
		{
			bool? status = exception_filter_Event?.Invoke (reason, kind, p_exception_filter);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule exception-filter
		//
		// traverse syntax tree node associated with any production of syntax rule exception-filter
		//

		public void Traverse (exception_filter p_exception_filter)
		{
			if (p_exception_filter.isLocked())
				return;
			p_exception_filter.dolock();
			exception_filter.production_kind kind = (exception_filter.production_kind) p_exception_filter.kind;
			p_exception_filter.turn_reset ();
			if (Raise_exception_filter_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_exception_filter))
			switch (kind)
			{
				case exception_filter.production_kind.g_exception_filter_1:
					// traverse syntax tree node associated with production
					// exception-filter: when '(' boolean-expression ')'

					if (Raise_exception_filter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_exception_filter))
						Traverse (p_exception_filter.m_boolean_expression);
					p_exception_filter.turn_inc ();
					Raise_exception_filter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_exception_filter);
				break;
			}
			Raise_exception_filter_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_exception_filter);
			p_exception_filter.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule exception-filter
		//

		public void TraverseCommon (exception_filter p_exception_filter)
		{
			exception_filter.production_kind kind = (exception_filter.production_kind) p_exception_filter.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_exception_filter))
			switch (kind)
			{
				case exception_filter.production_kind.g_exception_filter_1:
					// traverse syntax tree node associated with production
					// exception-filter: when '(' boolean-expression ')'

						TraverseCommon (p_exception_filter.m_when);
						TraverseCommon (p_exception_filter.m_lrb);
						TraverseCommon (p_exception_filter.m_boolean_expression);
						TraverseCommon (p_exception_filter.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_exception_filter);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule exception-filter

		//
		// create syntax tree node associated with production
		// exception-filter: when '(' boolean-expression ')'

		//

		public exception_filter exception_filter_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2)
		{
			exception_filter p_exception_filter_ref = new exception_filter(p_token, p_token_1, p_boolean_expression, p_token_2);
			p_token.parent = p_exception_filter_ref;
			p_token_1.parent = p_exception_filter_ref;
			p_boolean_expression.parent = p_exception_filter_ref;
			p_token_2.parent = p_exception_filter_ref;
			Raise_exception_filter_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, exception_filter.production_kind.g_exception_filter_1, p_exception_filter_ref);
			return p_exception_filter_ref;
		}
		#endregion
	};
}
