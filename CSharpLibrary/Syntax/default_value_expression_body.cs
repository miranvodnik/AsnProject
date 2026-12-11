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
	// class associated with syntax rule default-value-expression-body
	//

	[DataContract]
	public class	default_value_expression_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule default-value-expression-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule default-value-expression-body
		{
			g_default_value_expression_body_1 = 1,	// '(' type ')'

		};
		#endregion
		#region production markers associated with the syntax rule default-value-expression-body

		// markers associated with production: default-value-expression-body -> '(' type ')'

		public enum production_marker_1 : ushort
		{
			m_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule default-value-expression-body

		// Constructor declaration(s) associated with production(s) of syntax rule default-value-expression-body

		//
		// Constructor associated with the following production(s)
		// default-value-expression-body -> '(' type ')'

		//

		public default_value_expression_body (SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._default_value_expression_body_ID, (uint) production_kind.g_default_value_expression_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_type = p_type;
			children[2] = m_rrb = p_token_1;
		}

		public default_value_expression_body () { }

		// Copy constructor

		public default_value_expression_body (default_value_expression_body p_default_value_expression_body) : base (p_default_value_expression_body.id, p_default_value_expression_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_default_value_expression_body.appInfo;
			switch ((production_kind) p_default_value_expression_body.kind)
			{
				case production_kind.g_default_value_expression_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_default_value_expression_body.m_lrb != null) ? new SyntaxTreeToken (p_default_value_expression_body.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_type = (p_default_value_expression_body.m_type != null) ? new type (p_default_value_expression_body.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_rrb = (p_default_value_expression_body.m_rrb != null) ? new SyntaxTreeToken (p_default_value_expression_body.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "default_value_expression_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new default_value_expression_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_type?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule default-value-expression-body

		// Content changing function(s) associated with production(s) of syntax rule default-value-expression-body

		//
		// Content changing function associated with following production(s)
		// default-value-expression-body -> '(' type ')'

		//

		public void change(SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_default_value_expression_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_type = p_type;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule default-value-expression-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule default-value-expression-body

		//
		// emit production tree node associated with any production of syntax rule default-value-expression-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_default_value_expression_body_1:
					// emit syntax tree node associated with production
					// default-value-expression-body: '(' type ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule default-value-expression-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "default_value_expression_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_default_value_expression_body_1:
					// emit syntax tree node associated with production
					// default-value-expression-body: '(' type ')'

					s += "lrb";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule default-value-expression-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			default_value_expression_body.production_kind kind = (default_value_expression_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case default_value_expression_body.production_kind.g_default_value_expression_body_1:
					// traverse syntax tree node associated with production
					// default-value-expression-body: '(' type ')'

						m_lrb.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_type?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule default-value-expression-body
		//

		public void _init ()
		{
			m_lrb = null;
			m_type = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule default-value-expression-body

		// counter of all nodes associated with syntax rule default-value-expression-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule default-value-expression-body
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule default-value-expression-body

		// delegate function (callback) prototype associated with syntax rule default-value-expression-body
		public delegate bool default_value_expression_body_Callback (SyntaxTreeCallbackReason reason, default_value_expression_body.production_kind kind, default_value_expression_body p_default_value_expression_body);

		// event associated with syntax rule default-value-expression-body
		public event default_value_expression_body_Callback default_value_expression_body_Event;

		// event trigger associated with syntax rule default-value-expression-body
		public bool Raise_default_value_expression_body_Event (SyntaxTreeCallbackReason reason, default_value_expression_body.production_kind kind, default_value_expression_body p_default_value_expression_body)
		{
			bool? status = default_value_expression_body_Event?.Invoke (reason, kind, p_default_value_expression_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule default-value-expression-body
		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression-body
		//

		public void Traverse (default_value_expression_body p_default_value_expression_body)
		{
			if (p_default_value_expression_body.isLocked())
				return;
			p_default_value_expression_body.dolock();
			default_value_expression_body.production_kind kind = (default_value_expression_body.production_kind) p_default_value_expression_body.kind;
			p_default_value_expression_body.turn_reset ();
			if (Raise_default_value_expression_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_default_value_expression_body))
			switch (kind)
			{
				case default_value_expression_body.production_kind.g_default_value_expression_body_1:
					// traverse syntax tree node associated with production
					// default-value-expression-body: '(' type ')'

					if (Raise_default_value_expression_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_value_expression_body))
						Traverse (p_default_value_expression_body.m_type);
					p_default_value_expression_body.turn_inc ();
					Raise_default_value_expression_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_value_expression_body);
				break;
			}
			Raise_default_value_expression_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_default_value_expression_body);
			p_default_value_expression_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression-body
		//

		public void TraverseCommon (default_value_expression_body p_default_value_expression_body)
		{
			default_value_expression_body.production_kind kind = (default_value_expression_body.production_kind) p_default_value_expression_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_default_value_expression_body))
			switch (kind)
			{
				case default_value_expression_body.production_kind.g_default_value_expression_body_1:
					// traverse syntax tree node associated with production
					// default-value-expression-body: '(' type ')'

						TraverseCommon (p_default_value_expression_body.m_lrb);
						TraverseCommon (p_default_value_expression_body.m_type);
						TraverseCommon (p_default_value_expression_body.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_default_value_expression_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule default-value-expression-body

		//
		// create syntax tree node associated with production
		// default-value-expression-body: '(' type ')'

		//

		public default_value_expression_body default_value_expression_body_1 (SyntaxTreeToken p_token, type p_type, SyntaxTreeToken p_token_1)
		{
			default_value_expression_body p_default_value_expression_body_ref = new default_value_expression_body(p_token, p_type, p_token_1);
			p_token.parent = p_default_value_expression_body_ref;
			p_type.parent = p_default_value_expression_body_ref;
			p_token_1.parent = p_default_value_expression_body_ref;
			Raise_default_value_expression_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_value_expression_body.production_kind.g_default_value_expression_body_1, p_default_value_expression_body_ref);
			return p_default_value_expression_body_ref;
		}
		#endregion
	};
}
