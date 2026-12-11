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
	// class associated with syntax rule stackalloc-expression
	//

	[DataContract]
	public class	stackalloc_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule stackalloc-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule stackalloc-expression
		{
			g_stackalloc_expression_1 = 1,	// stackalloc unmanaged-type '[' expression ']'

			g_stackalloc_expression_2 = 2,	// stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

		};
		#endregion
		#region production markers associated with the syntax rule stackalloc-expression

		// markers associated with production: stackalloc-expression -> stackalloc unmanaged-type '[' expression ']'

		public enum production_marker_1 : ushort
		{
			m_unmanaged_type,
			m_expression,
			final
		};

		// markers associated with production: stackalloc-expression -> stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

		public enum production_marker_2 : ushort
		{
			m_unmanaged_type_optional,
			m_expression_optional,
			m_stackalloc_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule stackalloc-expression

		// Constructor declaration(s) associated with production(s) of syntax rule stackalloc-expression

		//
		// Constructor associated with the following production(s)
		// stackalloc-expression -> stackalloc unmanaged-type '[' expression ']'

		//

		public stackalloc_expression (SyntaxTreeToken p_token, unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._stackalloc_expression_ID, (uint) production_kind.g_stackalloc_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_stackalloc = p_token;
			children[1] = m_unmanaged_type = p_unmanaged_type;
			children[2] = m_lab = p_token_1;
			children[3] = m_expression = p_expression;
			children[4] = m_rab = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// stackalloc-expression -> stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

		//

		public stackalloc_expression (SyntaxTreeToken p_token, unmanaged_type_optional p_unmanaged_type_optional, SyntaxTreeToken p_token_1, expression_optional p_expression_optional, SyntaxTreeToken p_token_2, stackalloc_initializer p_stackalloc_initializer) : base ((uint) ProductionID._stackalloc_expression_ID, (uint) production_kind.g_stackalloc_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_stackalloc = p_token;
			children[1] = m_unmanaged_type_optional = p_unmanaged_type_optional;
			children[2] = m_lab = p_token_1;
			children[3] = m_expression_optional = p_expression_optional;
			children[4] = m_rab = p_token_2;
			children[5] = m_stackalloc_initializer = p_stackalloc_initializer;
		}

		public stackalloc_expression () { }

		// Copy constructor

		public stackalloc_expression (stackalloc_expression p_stackalloc_expression) : base (p_stackalloc_expression.id, p_stackalloc_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_stackalloc_expression.appInfo;
			switch ((production_kind) p_stackalloc_expression.kind)
			{
				case production_kind.g_stackalloc_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_stackalloc = (p_stackalloc_expression.m_stackalloc != null) ? new SyntaxTreeToken (p_stackalloc_expression.m_stackalloc) : null) != null) m_stackalloc.parent = this;
					if ((children [1] = m_unmanaged_type = (p_stackalloc_expression.m_unmanaged_type != null) ? new unmanaged_type (p_stackalloc_expression.m_unmanaged_type) : null) != null) m_unmanaged_type.parent = this;
					if ((children [2] = m_lab = (p_stackalloc_expression.m_lab != null) ? new SyntaxTreeToken (p_stackalloc_expression.m_lab) : null) != null) m_lab.parent = this;
					if ((children [3] = m_expression = (p_stackalloc_expression.m_expression != null) ? new expression (p_stackalloc_expression.m_expression) : null) != null) m_expression.parent = this;
					if ((children [4] = m_rab = (p_stackalloc_expression.m_rab != null) ? new SyntaxTreeToken (p_stackalloc_expression.m_rab) : null) != null) m_rab.parent = this;
					break;
				case production_kind.g_stackalloc_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_stackalloc = (p_stackalloc_expression.m_stackalloc != null) ? new SyntaxTreeToken (p_stackalloc_expression.m_stackalloc) : null) != null) m_stackalloc.parent = this;
					if ((children [1] = m_unmanaged_type_optional = (p_stackalloc_expression.m_unmanaged_type_optional != null) ? new unmanaged_type_optional (p_stackalloc_expression.m_unmanaged_type_optional) : null) != null) m_unmanaged_type_optional.parent = this;
					if ((children [2] = m_lab = (p_stackalloc_expression.m_lab != null) ? new SyntaxTreeToken (p_stackalloc_expression.m_lab) : null) != null) m_lab.parent = this;
					if ((children [3] = m_expression_optional = (p_stackalloc_expression.m_expression_optional != null) ? new expression_optional (p_stackalloc_expression.m_expression_optional) : null) != null) m_expression_optional.parent = this;
					if ((children [4] = m_rab = (p_stackalloc_expression.m_rab != null) ? new SyntaxTreeToken (p_stackalloc_expression.m_rab) : null) != null) m_rab.parent = this;
					if ((children [5] = m_stackalloc_initializer = (p_stackalloc_expression.m_stackalloc_initializer != null) ? new stackalloc_initializer (p_stackalloc_expression.m_stackalloc_initializer) : null) != null) m_stackalloc_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "stackalloc_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new stackalloc_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_stackalloc?.Dispose ();
			m_unmanaged_type?.Dispose ();
			m_lab?.Dispose ();
			m_expression?.Dispose ();
			m_rab?.Dispose ();
			m_unmanaged_type_optional?.Dispose ();
			m_expression_optional?.Dispose ();
			m_stackalloc_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule stackalloc-expression

		// Content changing function(s) associated with production(s) of syntax rule stackalloc-expression

		//
		// Content changing function associated with following production(s)
		// stackalloc-expression -> stackalloc unmanaged-type '[' expression ']'

		//

		public void change(SyntaxTreeToken p_token, unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_stackalloc = p_token;
			children [1] = m_unmanaged_type = p_unmanaged_type;
			children [2] = m_lab = p_token_1;
			children [3] = m_expression = p_expression;
			children [4] = m_rab = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// stackalloc-expression -> stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

		//

		public void change(SyntaxTreeToken p_token, unmanaged_type_optional p_unmanaged_type_optional, SyntaxTreeToken p_token_1, expression_optional p_expression_optional, SyntaxTreeToken p_token_2, stackalloc_initializer p_stackalloc_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_stackalloc_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_stackalloc = p_token;
			children [1] = m_unmanaged_type_optional = p_unmanaged_type_optional;
			children [2] = m_lab = p_token_1;
			children [3] = m_expression_optional = p_expression_optional;
			children [4] = m_rab = p_token_2;
			children [5] = m_stackalloc_initializer = p_stackalloc_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule stackalloc-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_stackalloc != null) && m_stackalloc.checkInclusion (element) ||
				(m_unmanaged_type != null) && m_unmanaged_type.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				(m_unmanaged_type_optional != null) && m_unmanaged_type_optional.checkInclusion (element) ||
				(m_expression_optional != null) && m_expression_optional.checkInclusion (element) ||
				(m_stackalloc_initializer != null) && m_stackalloc_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule stackalloc-expression

		//
		// emit production tree node associated with any production of syntax rule stackalloc-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_stackalloc_expression_1:
					// emit syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type '[' expression ']'

					s += m_stackalloc.Emit (depth - 1);
					s += " ";
					s += m_unmanaged_type.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
				case production_kind.g_stackalloc_expression_2:
					// emit syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

					s += m_stackalloc.Emit (depth - 1);
					s += " ";
					s += m_unmanaged_type_optional.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_expression_optional.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
					s += " ";
					s += m_stackalloc_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule stackalloc-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "stackalloc_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_stackalloc_expression_1:
					// emit syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type '[' expression ']'

					s += "stackalloc";
					s += ' ';
					s += m_unmanaged_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
				case production_kind.g_stackalloc_expression_2:
					// emit syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

					s += "stackalloc";
					s += ' ';
					s += m_unmanaged_type_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_expression_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
					s += ' ';
					s += m_stackalloc_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule stackalloc-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			stackalloc_expression.production_kind kind = (stackalloc_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case stackalloc_expression.production_kind.g_stackalloc_expression_1:
					// traverse syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type '[' expression ']'

						m_stackalloc.Visit (visitor, appData);
						m_unmanaged_type.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
				case stackalloc_expression.production_kind.g_stackalloc_expression_2:
					// traverse syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

						m_stackalloc.Visit (visitor, appData);
						m_unmanaged_type_optional.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_expression_optional.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
						m_stackalloc_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_stackalloc?.reparent (this);
			m_unmanaged_type?.reparent (this);
			m_lab?.reparent (this);
			m_expression?.reparent (this);
			m_rab?.reparent (this);
			m_unmanaged_type_optional?.reparent (this);
			m_expression_optional?.reparent (this);
			m_stackalloc_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule stackalloc-expression
		//

		public void _init ()
		{
			m_stackalloc = null;
			m_unmanaged_type = null;
			m_lab = null;
			m_expression = null;
			m_rab = null;
			m_unmanaged_type_optional = null;
			m_expression_optional = null;
			m_stackalloc_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule stackalloc-expression

		// counter of all nodes associated with syntax rule stackalloc-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule stackalloc-expression
		[DataMember (Name = "m_stackalloc")] public SyntaxTreeToken m_stackalloc { get; private set; }
		[DataMember (Name = "m_unmanaged_type")] public unmanaged_type m_unmanaged_type { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		[DataMember (Name = "m_unmanaged_type_optional")] public unmanaged_type_optional m_unmanaged_type_optional { get; private set; }
		[DataMember (Name = "m_expression_optional")] public expression_optional m_expression_optional { get; private set; }
		[DataMember (Name = "m_stackalloc_initializer")] public stackalloc_initializer m_stackalloc_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule stackalloc-expression

		// delegate function (callback) prototype associated with syntax rule stackalloc-expression
		public delegate bool stackalloc_expression_Callback (SyntaxTreeCallbackReason reason, stackalloc_expression.production_kind kind, stackalloc_expression p_stackalloc_expression);

		// event associated with syntax rule stackalloc-expression
		public event stackalloc_expression_Callback stackalloc_expression_Event;

		// event trigger associated with syntax rule stackalloc-expression
		public bool Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason reason, stackalloc_expression.production_kind kind, stackalloc_expression p_stackalloc_expression)
		{
			bool? status = stackalloc_expression_Event?.Invoke (reason, kind, p_stackalloc_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule stackalloc-expression
		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-expression
		//

		public void Traverse (stackalloc_expression p_stackalloc_expression)
		{
			if (p_stackalloc_expression.isLocked())
				return;
			p_stackalloc_expression.dolock();
			stackalloc_expression.production_kind kind = (stackalloc_expression.production_kind) p_stackalloc_expression.kind;
			p_stackalloc_expression.turn_reset ();
			if (Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_stackalloc_expression))
			switch (kind)
			{
				case stackalloc_expression.production_kind.g_stackalloc_expression_1:
					// traverse syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type '[' expression ']'

					if (Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression))
						Traverse (p_stackalloc_expression.m_unmanaged_type);
					p_stackalloc_expression.turn_inc ();
					if (Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression))
						Traverse (p_stackalloc_expression.m_expression);
					p_stackalloc_expression.turn_inc ();
					Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression);
				break;
				case stackalloc_expression.production_kind.g_stackalloc_expression_2:
					// traverse syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

					if (Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression))
						Traverse (p_stackalloc_expression.m_unmanaged_type_optional);
					p_stackalloc_expression.turn_inc ();
					if (Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression))
						Traverse (p_stackalloc_expression.m_expression_optional);
					p_stackalloc_expression.turn_inc ();
					if (Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression))
						Traverse (p_stackalloc_expression.m_stackalloc_initializer);
					p_stackalloc_expression.turn_inc ();
					Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_stackalloc_expression);
				break;
			}
			Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_stackalloc_expression);
			p_stackalloc_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule stackalloc-expression
		//

		public void TraverseCommon (stackalloc_expression p_stackalloc_expression)
		{
			stackalloc_expression.production_kind kind = (stackalloc_expression.production_kind) p_stackalloc_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_stackalloc_expression))
			switch (kind)
			{
				case stackalloc_expression.production_kind.g_stackalloc_expression_1:
					// traverse syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type '[' expression ']'

						TraverseCommon (p_stackalloc_expression.m_stackalloc);
						TraverseCommon (p_stackalloc_expression.m_unmanaged_type);
						TraverseCommon (p_stackalloc_expression.m_lab);
						TraverseCommon (p_stackalloc_expression.m_expression);
						TraverseCommon (p_stackalloc_expression.m_rab);
				break;
				case stackalloc_expression.production_kind.g_stackalloc_expression_2:
					// traverse syntax tree node associated with production
					// stackalloc-expression: stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

						TraverseCommon (p_stackalloc_expression.m_stackalloc);
						TraverseCommon (p_stackalloc_expression.m_unmanaged_type_optional);
						TraverseCommon (p_stackalloc_expression.m_lab);
						TraverseCommon (p_stackalloc_expression.m_expression_optional);
						TraverseCommon (p_stackalloc_expression.m_rab);
						TraverseCommon (p_stackalloc_expression.m_stackalloc_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_stackalloc_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule stackalloc-expression

		//
		// create syntax tree node associated with production
		// stackalloc-expression: stackalloc unmanaged-type '[' expression ']'

		//

		public stackalloc_expression stackalloc_expression_1 (SyntaxTreeToken p_token, unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			stackalloc_expression p_stackalloc_expression_ref = new stackalloc_expression(p_token, p_unmanaged_type, p_token_1, p_expression, p_token_2);
			p_token.parent = p_stackalloc_expression_ref;
			p_unmanaged_type.parent = p_stackalloc_expression_ref;
			p_token_1.parent = p_stackalloc_expression_ref;
			p_expression.parent = p_stackalloc_expression_ref;
			p_token_2.parent = p_stackalloc_expression_ref;
			Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_expression.production_kind.g_stackalloc_expression_1, p_stackalloc_expression_ref);
			return p_stackalloc_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// stackalloc-expression: stackalloc unmanaged-type-optional '[' expression-optional ']' stackalloc-initializer

		//

		public stackalloc_expression stackalloc_expression_2 (SyntaxTreeToken p_token, unmanaged_type_optional p_unmanaged_type_optional, SyntaxTreeToken p_token_1, expression_optional p_expression_optional, SyntaxTreeToken p_token_2, stackalloc_initializer p_stackalloc_initializer)
		{
			stackalloc_expression p_stackalloc_expression_ref = new stackalloc_expression(p_token, p_unmanaged_type_optional, p_token_1, p_expression_optional, p_token_2, p_stackalloc_initializer);
			p_token.parent = p_stackalloc_expression_ref;
			p_unmanaged_type_optional.parent = p_stackalloc_expression_ref;
			p_token_1.parent = p_stackalloc_expression_ref;
			p_expression_optional.parent = p_stackalloc_expression_ref;
			p_token_2.parent = p_stackalloc_expression_ref;
			p_stackalloc_initializer.parent = p_stackalloc_expression_ref;
			Raise_stackalloc_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, stackalloc_expression.production_kind.g_stackalloc_expression_2, p_stackalloc_expression_ref);
			return p_stackalloc_expression_ref;
		}
		#endregion
	};
}
