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
	// class associated with syntax rule member-declarator
	//

	[DataContract]
	public class	member_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule member-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule member-declarator
		{
			g_member_declarator_1 = 1,	// simple-name

			g_member_declarator_2 = 2,	// member-access

			g_member_declarator_3 = 3,	// null-conditional-projection-initializer

			g_member_declarator_4 = 4,	// base-access

			g_member_declarator_5 = 5,	// identifier '=' expression

		};
		#endregion
		#region production markers associated with the syntax rule member-declarator

		// markers associated with production: member-declarator -> simple-name

		public enum production_marker_1 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: member-declarator -> member-access

		public enum production_marker_2 : ushort
		{
			m_member_access,
			final
		};

		// markers associated with production: member-declarator -> null-conditional-projection-initializer

		public enum production_marker_3 : ushort
		{
			m_null_conditional_projection_initializer,
			final
		};

		// markers associated with production: member-declarator -> base-access

		public enum production_marker_4 : ushort
		{
			m_base_access,
			final
		};

		// markers associated with production: member-declarator -> identifier '=' expression

		public enum production_marker_5 : ushort
		{
			m_identifier,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule member-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule member-declarator

		//
		// Constructor associated with the following production(s)
		// member-declarator -> simple-name

		//

		public member_declarator (simple_name p_simple_name) : base ((uint) ProductionID._member_declarator_ID, (uint) production_kind.g_member_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// member-declarator -> member-access

		//

		public member_declarator (member_access p_member_access) : base ((uint) ProductionID._member_declarator_ID, (uint) production_kind.g_member_declarator_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_member_access = p_member_access;
		}

		//
		// Constructor associated with the following production(s)
		// member-declarator -> null-conditional-projection-initializer

		//

		public member_declarator (null_conditional_projection_initializer p_null_conditional_projection_initializer) : base ((uint) ProductionID._member_declarator_ID, (uint) production_kind.g_member_declarator_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_null_conditional_projection_initializer = p_null_conditional_projection_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// member-declarator -> base-access

		//

		public member_declarator (base_access p_base_access) : base ((uint) ProductionID._member_declarator_ID, (uint) production_kind.g_member_declarator_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_base_access = p_base_access;
		}

		//
		// Constructor associated with the following production(s)
		// member-declarator -> identifier '=' expression

		//

		public member_declarator (identifier p_identifier, SyntaxTreeToken p_token, expression p_expression) : base ((uint) ProductionID._member_declarator_ID, (uint) production_kind.g_member_declarator_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_identifier = p_identifier;
			children[1] = m_equ_op = p_token;
			children[2] = m_expression = p_expression;
		}

		public member_declarator () { }

		// Copy constructor

		public member_declarator (member_declarator p_member_declarator) : base (p_member_declarator.id, p_member_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_member_declarator.appInfo;
			switch ((production_kind) p_member_declarator.kind)
			{
				case production_kind.g_member_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_simple_name = (p_member_declarator.m_simple_name != null) ? new simple_name (p_member_declarator.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_member_declarator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_member_access = (p_member_declarator.m_member_access != null) ? new member_access (p_member_declarator.m_member_access) : null) != null) m_member_access.parent = this;
					break;
				case production_kind.g_member_declarator_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_conditional_projection_initializer = (p_member_declarator.m_null_conditional_projection_initializer != null) ? new null_conditional_projection_initializer (p_member_declarator.m_null_conditional_projection_initializer) : null) != null) m_null_conditional_projection_initializer.parent = this;
					break;
				case production_kind.g_member_declarator_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_base_access = (p_member_declarator.m_base_access != null) ? new base_access (p_member_declarator.m_base_access) : null) != null) m_base_access.parent = this;
					break;
				case production_kind.g_member_declarator_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_identifier = (p_member_declarator.m_identifier != null) ? new identifier (p_member_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_equ_op = (p_member_declarator.m_equ_op != null) ? new SyntaxTreeToken (p_member_declarator.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [2] = m_expression = (p_member_declarator.m_expression != null) ? new expression (p_member_declarator.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "member_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new member_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_simple_name?.Dispose ();
			m_member_access?.Dispose ();
			m_null_conditional_projection_initializer?.Dispose ();
			m_base_access?.Dispose ();
			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule member-declarator

		// Content changing function(s) associated with production(s) of syntax rule member-declarator

		//
		// Content changing function associated with following production(s)
		// member-declarator -> simple-name

		//

		public void change(simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-declarator -> member-access

		//

		public void change(member_access p_member_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_declarator_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_member_access = p_member_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-declarator -> null-conditional-projection-initializer

		//

		public void change(null_conditional_projection_initializer p_null_conditional_projection_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_declarator_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_null_conditional_projection_initializer = p_null_conditional_projection_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-declarator -> base-access

		//

		public void change(base_access p_base_access)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_declarator_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_base_access = p_base_access;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// member-declarator -> identifier '=' expression

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_member_declarator_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_identifier = p_identifier;
			children [1] = m_equ_op = p_token;
			children [2] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule member-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				(m_member_access != null) && m_member_access.checkInclusion (element) ||
				(m_null_conditional_projection_initializer != null) && m_null_conditional_projection_initializer.checkInclusion (element) ||
				(m_base_access != null) && m_base_access.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule member-declarator

		//
		// emit production tree node associated with any production of syntax rule member-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_member_declarator_1:
					// emit syntax tree node associated with production
					// member-declarator: simple-name

					s += m_simple_name.Emit (depth - 1);
				break;
				case production_kind.g_member_declarator_2:
					// emit syntax tree node associated with production
					// member-declarator: member-access

					s += m_member_access.Emit (depth - 1);
				break;
				case production_kind.g_member_declarator_3:
					// emit syntax tree node associated with production
					// member-declarator: null-conditional-projection-initializer

					s += m_null_conditional_projection_initializer.Emit (depth - 1);
				break;
				case production_kind.g_member_declarator_4:
					// emit syntax tree node associated with production
					// member-declarator: base-access

					s += m_base_access.Emit (depth - 1);
				break;
				case production_kind.g_member_declarator_5:
					// emit syntax tree node associated with production
					// member-declarator: identifier '=' expression

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule member-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "member_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_member_declarator_1:
					// emit syntax tree node associated with production
					// member-declarator: simple-name

					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_declarator_2:
					// emit syntax tree node associated with production
					// member-declarator: member-access

					s += m_member_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_declarator_3:
					// emit syntax tree node associated with production
					// member-declarator: null-conditional-projection-initializer

					s += m_null_conditional_projection_initializer.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_declarator_4:
					// emit syntax tree node associated with production
					// member-declarator: base-access

					s += m_base_access.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_member_declarator_5:
					// emit syntax tree node associated with production
					// member-declarator: identifier '=' expression

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule member-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule member-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			member_declarator.production_kind kind = (member_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case member_declarator.production_kind.g_member_declarator_1:
					// traverse syntax tree node associated with production
					// member-declarator: simple-name

						m_simple_name.Visit (visitor, appData);
				break;
				case member_declarator.production_kind.g_member_declarator_2:
					// traverse syntax tree node associated with production
					// member-declarator: member-access

						m_member_access.Visit (visitor, appData);
				break;
				case member_declarator.production_kind.g_member_declarator_3:
					// traverse syntax tree node associated with production
					// member-declarator: null-conditional-projection-initializer

						m_null_conditional_projection_initializer.Visit (visitor, appData);
				break;
				case member_declarator.production_kind.g_member_declarator_4:
					// traverse syntax tree node associated with production
					// member-declarator: base-access

						m_base_access.Visit (visitor, appData);
				break;
				case member_declarator.production_kind.g_member_declarator_5:
					// traverse syntax tree node associated with production
					// member-declarator: identifier '=' expression

						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_simple_name?.reparent (this);
			m_member_access?.reparent (this);
			m_null_conditional_projection_initializer?.reparent (this);
			m_base_access?.reparent (this);
			m_identifier?.reparent (this);
			m_equ_op?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule member-declarator
		//

		public void _init ()
		{
			m_simple_name = null;
			m_member_access = null;
			m_null_conditional_projection_initializer = null;
			m_base_access = null;
			m_identifier = null;
			m_equ_op = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule member-declarator

		// counter of all nodes associated with syntax rule member-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule member-declarator
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_member_access")] public member_access m_member_access { get; private set; }
		[DataMember (Name = "m_null_conditional_projection_initializer")] public null_conditional_projection_initializer m_null_conditional_projection_initializer { get; private set; }
		[DataMember (Name = "m_base_access")] public base_access m_base_access { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule member-declarator

		// delegate function (callback) prototype associated with syntax rule member-declarator
		public delegate bool member_declarator_Callback (SyntaxTreeCallbackReason reason, member_declarator.production_kind kind, member_declarator p_member_declarator);

		// event associated with syntax rule member-declarator
		public event member_declarator_Callback member_declarator_Event;

		// event trigger associated with syntax rule member-declarator
		public bool Raise_member_declarator_Event (SyntaxTreeCallbackReason reason, member_declarator.production_kind kind, member_declarator p_member_declarator)
		{
			bool? status = member_declarator_Event?.Invoke (reason, kind, p_member_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule member-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule member-declarator
		//

		public void Traverse (member_declarator p_member_declarator)
		{
			if (p_member_declarator.isLocked())
				return;
			p_member_declarator.dolock();
			member_declarator.production_kind kind = (member_declarator.production_kind) p_member_declarator.kind;
			p_member_declarator.turn_reset ();
			if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_member_declarator))
			switch (kind)
			{
				case member_declarator.production_kind.g_member_declarator_1:
					// traverse syntax tree node associated with production
					// member-declarator: simple-name

					if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator))
						Traverse (p_member_declarator.m_simple_name);
					p_member_declarator.turn_inc ();
					Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator);
				break;
				case member_declarator.production_kind.g_member_declarator_2:
					// traverse syntax tree node associated with production
					// member-declarator: member-access

					if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator))
						Traverse (p_member_declarator.m_member_access);
					p_member_declarator.turn_inc ();
					Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator);
				break;
				case member_declarator.production_kind.g_member_declarator_3:
					// traverse syntax tree node associated with production
					// member-declarator: null-conditional-projection-initializer

					if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator))
						Traverse (p_member_declarator.m_null_conditional_projection_initializer);
					p_member_declarator.turn_inc ();
					Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator);
				break;
				case member_declarator.production_kind.g_member_declarator_4:
					// traverse syntax tree node associated with production
					// member-declarator: base-access

					if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator))
						Traverse (p_member_declarator.m_base_access);
					p_member_declarator.turn_inc ();
					Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator);
				break;
				case member_declarator.production_kind.g_member_declarator_5:
					// traverse syntax tree node associated with production
					// member-declarator: identifier '=' expression

					if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator))
						Traverse (p_member_declarator.m_identifier);
					p_member_declarator.turn_inc ();
					if (Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator))
						Traverse (p_member_declarator.m_expression);
					p_member_declarator.turn_inc ();
					Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_member_declarator);
				break;
			}
			Raise_member_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_member_declarator);
			p_member_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule member-declarator
		//

		public void TraverseCommon (member_declarator p_member_declarator)
		{
			member_declarator.production_kind kind = (member_declarator.production_kind) p_member_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_member_declarator))
			switch (kind)
			{
				case member_declarator.production_kind.g_member_declarator_1:
					// traverse syntax tree node associated with production
					// member-declarator: simple-name

						TraverseCommon (p_member_declarator.m_simple_name);
				break;
				case member_declarator.production_kind.g_member_declarator_2:
					// traverse syntax tree node associated with production
					// member-declarator: member-access

						TraverseCommon (p_member_declarator.m_member_access);
				break;
				case member_declarator.production_kind.g_member_declarator_3:
					// traverse syntax tree node associated with production
					// member-declarator: null-conditional-projection-initializer

						TraverseCommon (p_member_declarator.m_null_conditional_projection_initializer);
				break;
				case member_declarator.production_kind.g_member_declarator_4:
					// traverse syntax tree node associated with production
					// member-declarator: base-access

						TraverseCommon (p_member_declarator.m_base_access);
				break;
				case member_declarator.production_kind.g_member_declarator_5:
					// traverse syntax tree node associated with production
					// member-declarator: identifier '=' expression

						TraverseCommon (p_member_declarator.m_identifier);
						TraverseCommon (p_member_declarator.m_equ_op);
						TraverseCommon (p_member_declarator.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_member_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule member-declarator

		//
		// create syntax tree node associated with production
		// member-declarator: simple-name

		//

		public member_declarator member_declarator_1 (simple_name p_simple_name)
		{
			member_declarator p_member_declarator_ref = new member_declarator(p_simple_name);
			p_simple_name.parent = p_member_declarator_ref;
			Raise_member_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_declarator.production_kind.g_member_declarator_1, p_member_declarator_ref);
			return p_member_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// member-declarator: member-access

		//

		public member_declarator member_declarator_2 (member_access p_member_access)
		{
			member_declarator p_member_declarator_ref = new member_declarator(p_member_access);
			p_member_access.parent = p_member_declarator_ref;
			Raise_member_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_declarator.production_kind.g_member_declarator_2, p_member_declarator_ref);
			return p_member_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// member-declarator: null-conditional-projection-initializer

		//

		public member_declarator member_declarator_3 (null_conditional_projection_initializer p_null_conditional_projection_initializer)
		{
			member_declarator p_member_declarator_ref = new member_declarator(p_null_conditional_projection_initializer);
			p_null_conditional_projection_initializer.parent = p_member_declarator_ref;
			Raise_member_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_declarator.production_kind.g_member_declarator_3, p_member_declarator_ref);
			return p_member_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// member-declarator: base-access

		//

		public member_declarator member_declarator_4 (base_access p_base_access)
		{
			member_declarator p_member_declarator_ref = new member_declarator(p_base_access);
			p_base_access.parent = p_member_declarator_ref;
			Raise_member_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_declarator.production_kind.g_member_declarator_4, p_member_declarator_ref);
			return p_member_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// member-declarator: identifier '=' expression

		//

		public member_declarator member_declarator_5 (identifier p_identifier, SyntaxTreeToken p_token, expression p_expression)
		{
			member_declarator p_member_declarator_ref = new member_declarator(p_identifier, p_token, p_expression);
			p_identifier.parent = p_member_declarator_ref;
			p_token.parent = p_member_declarator_ref;
			p_expression.parent = p_member_declarator_ref;
			Raise_member_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, member_declarator.production_kind.g_member_declarator_5, p_member_declarator_ref);
			return p_member_declarator_ref;
		}
		#endregion
	};
}
