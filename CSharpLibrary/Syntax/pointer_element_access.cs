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
	// class associated with syntax rule pointer-element-access
	//

	[DataContract]
	public class	pointer_element_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule pointer-element-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule pointer-element-access
		{
			g_pointer_element_access_1 = 1,	// primary-no-array-creation-expression '[' expression ']'

		};
		#endregion
		#region production markers associated with the syntax rule pointer-element-access

		// markers associated with production: pointer-element-access -> primary-no-array-creation-expression '[' expression ']'

		public enum production_marker_1 : ushort
		{
			m_primary_no_array_creation_expression,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule pointer-element-access

		// Constructor declaration(s) associated with production(s) of syntax rule pointer-element-access

		//
		// Constructor associated with the following production(s)
		// pointer-element-access -> primary-no-array-creation-expression '[' expression ']'

		//

		public pointer_element_access (primary_no_array_creation_expression p_primary_no_array_creation_expression, SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._pointer_element_access_ID, (uint) production_kind.g_pointer_element_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_primary_no_array_creation_expression = p_primary_no_array_creation_expression;
			children[1] = m_lab = p_token;
			children[2] = m_expression = p_expression;
			children[3] = m_rab = p_token_1;
		}

		public pointer_element_access () { }

		// Copy constructor

		public pointer_element_access (pointer_element_access p_pointer_element_access) : base (p_pointer_element_access.id, p_pointer_element_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_pointer_element_access.appInfo;
			switch ((production_kind) p_pointer_element_access.kind)
			{
				case production_kind.g_pointer_element_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_primary_no_array_creation_expression = (p_pointer_element_access.m_primary_no_array_creation_expression != null) ? new primary_no_array_creation_expression (p_pointer_element_access.m_primary_no_array_creation_expression) : null) != null) m_primary_no_array_creation_expression.parent = this;
					if ((children [1] = m_lab = (p_pointer_element_access.m_lab != null) ? new SyntaxTreeToken (p_pointer_element_access.m_lab) : null) != null) m_lab.parent = this;
					if ((children [2] = m_expression = (p_pointer_element_access.m_expression != null) ? new expression (p_pointer_element_access.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_rab = (p_pointer_element_access.m_rab != null) ? new SyntaxTreeToken (p_pointer_element_access.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "pointer_element_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new pointer_element_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_no_array_creation_expression?.Dispose ();
			m_lab?.Dispose ();
			m_expression?.Dispose ();
			m_rab?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule pointer-element-access

		// Content changing function(s) associated with production(s) of syntax rule pointer-element-access

		//
		// Content changing function associated with following production(s)
		// pointer-element-access -> primary-no-array-creation-expression '[' expression ']'

		//

		public void change(primary_no_array_creation_expression p_primary_no_array_creation_expression, SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_pointer_element_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_primary_no_array_creation_expression = p_primary_no_array_creation_expression;
			children [1] = m_lab = p_token;
			children [2] = m_expression = p_expression;
			children [3] = m_rab = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule pointer-element-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_no_array_creation_expression != null) && m_primary_no_array_creation_expression.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule pointer-element-access

		//
		// emit production tree node associated with any production of syntax rule pointer-element-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_pointer_element_access_1:
					// emit syntax tree node associated with production
					// pointer-element-access: primary-no-array-creation-expression '[' expression ']'

					s += m_primary_no_array_creation_expression.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule pointer-element-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "pointer_element_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_pointer_element_access_1:
					// emit syntax tree node associated with production
					// pointer-element-access: primary-no-array-creation-expression '[' expression ']'

					s += m_primary_no_array_creation_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule pointer-element-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule pointer-element-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			pointer_element_access.production_kind kind = (pointer_element_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case pointer_element_access.production_kind.g_pointer_element_access_1:
					// traverse syntax tree node associated with production
					// pointer-element-access: primary-no-array-creation-expression '[' expression ']'

						m_primary_no_array_creation_expression.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_no_array_creation_expression?.reparent (this);
			m_lab?.reparent (this);
			m_expression?.reparent (this);
			m_rab?.reparent (this);
		}

		//
		// initialize object associated with syntax rule pointer-element-access
		//

		public void _init ()
		{
			m_primary_no_array_creation_expression = null;
			m_lab = null;
			m_expression = null;
			m_rab = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule pointer-element-access

		// counter of all nodes associated with syntax rule pointer-element-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule pointer-element-access
		[DataMember (Name = "m_primary_no_array_creation_expression")] public primary_no_array_creation_expression m_primary_no_array_creation_expression { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule pointer-element-access

		// delegate function (callback) prototype associated with syntax rule pointer-element-access
		public delegate bool pointer_element_access_Callback (SyntaxTreeCallbackReason reason, pointer_element_access.production_kind kind, pointer_element_access p_pointer_element_access);

		// event associated with syntax rule pointer-element-access
		public event pointer_element_access_Callback pointer_element_access_Event;

		// event trigger associated with syntax rule pointer-element-access
		public bool Raise_pointer_element_access_Event (SyntaxTreeCallbackReason reason, pointer_element_access.production_kind kind, pointer_element_access p_pointer_element_access)
		{
			bool? status = pointer_element_access_Event?.Invoke (reason, kind, p_pointer_element_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule pointer-element-access
		//
		// traverse syntax tree node associated with any production of syntax rule pointer-element-access
		//

		public void Traverse (pointer_element_access p_pointer_element_access)
		{
			if (p_pointer_element_access.isLocked())
				return;
			p_pointer_element_access.dolock();
			pointer_element_access.production_kind kind = (pointer_element_access.production_kind) p_pointer_element_access.kind;
			p_pointer_element_access.turn_reset ();
			if (Raise_pointer_element_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_pointer_element_access))
			switch (kind)
			{
				case pointer_element_access.production_kind.g_pointer_element_access_1:
					// traverse syntax tree node associated with production
					// pointer-element-access: primary-no-array-creation-expression '[' expression ']'

					if (Raise_pointer_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_element_access))
						Traverse (p_pointer_element_access.m_primary_no_array_creation_expression);
					p_pointer_element_access.turn_inc ();
					if (Raise_pointer_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_element_access))
						Traverse (p_pointer_element_access.m_expression);
					p_pointer_element_access.turn_inc ();
					Raise_pointer_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_element_access);
				break;
			}
			Raise_pointer_element_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_pointer_element_access);
			p_pointer_element_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule pointer-element-access
		//

		public void TraverseCommon (pointer_element_access p_pointer_element_access)
		{
			pointer_element_access.production_kind kind = (pointer_element_access.production_kind) p_pointer_element_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_pointer_element_access))
			switch (kind)
			{
				case pointer_element_access.production_kind.g_pointer_element_access_1:
					// traverse syntax tree node associated with production
					// pointer-element-access: primary-no-array-creation-expression '[' expression ']'

						TraverseCommon (p_pointer_element_access.m_primary_no_array_creation_expression);
						TraverseCommon (p_pointer_element_access.m_lab);
						TraverseCommon (p_pointer_element_access.m_expression);
						TraverseCommon (p_pointer_element_access.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_pointer_element_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule pointer-element-access

		//
		// create syntax tree node associated with production
		// pointer-element-access: primary-no-array-creation-expression '[' expression ']'

		//

		public pointer_element_access pointer_element_access_1 (primary_no_array_creation_expression p_primary_no_array_creation_expression, SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			pointer_element_access p_pointer_element_access_ref = new pointer_element_access(p_primary_no_array_creation_expression, p_token, p_expression, p_token_1);
			p_primary_no_array_creation_expression.parent = p_pointer_element_access_ref;
			p_token.parent = p_pointer_element_access_ref;
			p_expression.parent = p_pointer_element_access_ref;
			p_token_1.parent = p_pointer_element_access_ref;
			Raise_pointer_element_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pointer_element_access.production_kind.g_pointer_element_access_1, p_pointer_element_access_ref);
			return p_pointer_element_access_ref;
		}
		#endregion
	};
}
