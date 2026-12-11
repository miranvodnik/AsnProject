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
	// class associated with syntax rule default-value-expression
	//

	[DataContract]
	public class	default_value_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule default-value-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule default-value-expression
		{
			g_default_value_expression_1 = 1,	// default default-value-expression-body-optional

		};
		#endregion
		#region production markers associated with the syntax rule default-value-expression

		// markers associated with production: default-value-expression -> default default-value-expression-body-optional

		public enum production_marker_1 : ushort
		{
			m_default_value_expression_body_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule default-value-expression

		// Constructor declaration(s) associated with production(s) of syntax rule default-value-expression

		//
		// Constructor associated with the following production(s)
		// default-value-expression -> default default-value-expression-body-optional

		//

		public default_value_expression (SyntaxTreeToken p_token, default_value_expression_body_optional p_default_value_expression_body_optional) : base ((uint) ProductionID._default_value_expression_ID, (uint) production_kind.g_default_value_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_default = p_token;
			children[1] = m_default_value_expression_body_optional = p_default_value_expression_body_optional;
		}

		public default_value_expression () { }

		// Copy constructor

		public default_value_expression (default_value_expression p_default_value_expression) : base (p_default_value_expression.id, p_default_value_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_default_value_expression.appInfo;
			switch ((production_kind) p_default_value_expression.kind)
			{
				case production_kind.g_default_value_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_default = (p_default_value_expression.m_default != null) ? new SyntaxTreeToken (p_default_value_expression.m_default) : null) != null) m_default.parent = this;
					if ((children [1] = m_default_value_expression_body_optional = (p_default_value_expression.m_default_value_expression_body_optional != null) ? new default_value_expression_body_optional (p_default_value_expression.m_default_value_expression_body_optional) : null) != null) m_default_value_expression_body_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "default_value_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new default_value_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_default?.Dispose ();
			m_default_value_expression_body_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule default-value-expression

		// Content changing function(s) associated with production(s) of syntax rule default-value-expression

		//
		// Content changing function associated with following production(s)
		// default-value-expression -> default default-value-expression-body-optional

		//

		public void change(SyntaxTreeToken p_token, default_value_expression_body_optional p_default_value_expression_body_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_default_value_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_default = p_token;
			children [1] = m_default_value_expression_body_optional = p_default_value_expression_body_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule default-value-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_default != null) && m_default.checkInclusion (element) ||
				(m_default_value_expression_body_optional != null) && m_default_value_expression_body_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule default-value-expression

		//
		// emit production tree node associated with any production of syntax rule default-value-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_default_value_expression_1:
					// emit syntax tree node associated with production
					// default-value-expression: default default-value-expression-body-optional

					s += m_default.Emit (depth - 1);
					s += " ";
					s += m_default_value_expression_body_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule default-value-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "default_value_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_default_value_expression_1:
					// emit syntax tree node associated with production
					// default-value-expression: default default-value-expression-body-optional

					s += "default";
					s += ' ';
					s += m_default_value_expression_body_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule default-value-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			default_value_expression.production_kind kind = (default_value_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case default_value_expression.production_kind.g_default_value_expression_1:
					// traverse syntax tree node associated with production
					// default-value-expression: default default-value-expression-body-optional

						m_default.Visit (visitor, appData);
						m_default_value_expression_body_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_default?.reparent (this);
			m_default_value_expression_body_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule default-value-expression
		//

		public void _init ()
		{
			m_default = null;
			m_default_value_expression_body_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule default-value-expression

		// counter of all nodes associated with syntax rule default-value-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule default-value-expression
		[DataMember (Name = "m_default")] public SyntaxTreeToken m_default { get; private set; }
		[DataMember (Name = "m_default_value_expression_body_optional")] public default_value_expression_body_optional m_default_value_expression_body_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule default-value-expression

		// delegate function (callback) prototype associated with syntax rule default-value-expression
		public delegate bool default_value_expression_Callback (SyntaxTreeCallbackReason reason, default_value_expression.production_kind kind, default_value_expression p_default_value_expression);

		// event associated with syntax rule default-value-expression
		public event default_value_expression_Callback default_value_expression_Event;

		// event trigger associated with syntax rule default-value-expression
		public bool Raise_default_value_expression_Event (SyntaxTreeCallbackReason reason, default_value_expression.production_kind kind, default_value_expression p_default_value_expression)
		{
			bool? status = default_value_expression_Event?.Invoke (reason, kind, p_default_value_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule default-value-expression
		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression
		//

		public void Traverse (default_value_expression p_default_value_expression)
		{
			if (p_default_value_expression.isLocked())
				return;
			p_default_value_expression.dolock();
			default_value_expression.production_kind kind = (default_value_expression.production_kind) p_default_value_expression.kind;
			p_default_value_expression.turn_reset ();
			if (Raise_default_value_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_default_value_expression))
			switch (kind)
			{
				case default_value_expression.production_kind.g_default_value_expression_1:
					// traverse syntax tree node associated with production
					// default-value-expression: default default-value-expression-body-optional

					if (Raise_default_value_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_value_expression))
						Traverse (p_default_value_expression.m_default_value_expression_body_optional);
					p_default_value_expression.turn_inc ();
					Raise_default_value_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_default_value_expression);
				break;
			}
			Raise_default_value_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_default_value_expression);
			p_default_value_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule default-value-expression
		//

		public void TraverseCommon (default_value_expression p_default_value_expression)
		{
			default_value_expression.production_kind kind = (default_value_expression.production_kind) p_default_value_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_default_value_expression))
			switch (kind)
			{
				case default_value_expression.production_kind.g_default_value_expression_1:
					// traverse syntax tree node associated with production
					// default-value-expression: default default-value-expression-body-optional

						TraverseCommon (p_default_value_expression.m_default);
						TraverseCommon (p_default_value_expression.m_default_value_expression_body_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_default_value_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule default-value-expression

		//
		// create syntax tree node associated with production
		// default-value-expression: default default-value-expression-body-optional

		//

		public default_value_expression default_value_expression_1 (SyntaxTreeToken p_token, default_value_expression_body_optional p_default_value_expression_body_optional)
		{
			default_value_expression p_default_value_expression_ref = new default_value_expression(p_token, p_default_value_expression_body_optional);
			p_token.parent = p_default_value_expression_ref;
			p_default_value_expression_body_optional.parent = p_default_value_expression_ref;
			Raise_default_value_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, default_value_expression.production_kind.g_default_value_expression_1, p_default_value_expression_ref);
			return p_default_value_expression_ref;
		}
		#endregion
	};
}
