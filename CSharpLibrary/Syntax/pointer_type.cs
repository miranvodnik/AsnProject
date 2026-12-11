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
	// class associated with syntax rule pointer-type
	//

	[DataContract]
	public class	pointer_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule pointer-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule pointer-type
		{
			g_pointer_type_1 = 1,	// unmanaged-type '*'

			g_pointer_type_2 = 2,	// void '*'

		};
		#endregion
		#region production markers associated with the syntax rule pointer-type

		// markers associated with production: pointer-type -> unmanaged-type '*'

		public enum production_marker_1 : ushort
		{
			m_unmanaged_type,
			final
		};

		// markers associated with production: pointer-type -> void '*'

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule pointer-type

		// Constructor declaration(s) associated with production(s) of syntax rule pointer-type

		//
		// Constructor associated with the following production(s)
		// pointer-type -> unmanaged-type '*'

		//

		public pointer_type (unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token) : base ((uint) ProductionID._pointer_type_ID, (uint) production_kind.g_pointer_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_unmanaged_type = p_unmanaged_type;
			children[1] = m_mul_op = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// pointer-type -> void '*'

		//

		public pointer_type (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._pointer_type_ID, (uint) production_kind.g_pointer_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_void = p_token;
			children[1] = m_mul_op = p_token_1;
		}

		public pointer_type () { }

		// Copy constructor

		public pointer_type (pointer_type p_pointer_type) : base (p_pointer_type.id, p_pointer_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_pointer_type.appInfo;
			switch ((production_kind) p_pointer_type.kind)
			{
				case production_kind.g_pointer_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_unmanaged_type = (p_pointer_type.m_unmanaged_type != null) ? new unmanaged_type (p_pointer_type.m_unmanaged_type) : null) != null) m_unmanaged_type.parent = this;
					if ((children [1] = m_mul_op = (p_pointer_type.m_mul_op != null) ? new SyntaxTreeToken (p_pointer_type.m_mul_op) : null) != null) m_mul_op.parent = this;
					break;
				case production_kind.g_pointer_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_void = (p_pointer_type.m_void != null) ? new SyntaxTreeToken (p_pointer_type.m_void) : null) != null) m_void.parent = this;
					if ((children [1] = m_mul_op = (p_pointer_type.m_mul_op != null) ? new SyntaxTreeToken (p_pointer_type.m_mul_op) : null) != null) m_mul_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "pointer_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new pointer_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unmanaged_type?.Dispose ();
			m_mul_op?.Dispose ();
			m_void?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule pointer-type

		// Content changing function(s) associated with production(s) of syntax rule pointer-type

		//
		// Content changing function associated with following production(s)
		// pointer-type -> unmanaged-type '*'

		//

		public void change(unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_pointer_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_unmanaged_type = p_unmanaged_type;
			children [1] = m_mul_op = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// pointer-type -> void '*'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_pointer_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_void = p_token;
			children [1] = m_mul_op = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule pointer-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unmanaged_type != null) && m_unmanaged_type.checkInclusion (element) ||
				(m_mul_op != null) && m_mul_op.checkInclusion (element) ||
				(m_void != null) && m_void.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule pointer-type

		//
		// emit production tree node associated with any production of syntax rule pointer-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_pointer_type_1:
					// emit syntax tree node associated with production
					// pointer-type: unmanaged-type '*'

					s += m_unmanaged_type.Emit (depth - 1);
					s += " ";
					s += m_mul_op.Emit (depth - 1);
				break;
				case production_kind.g_pointer_type_2:
					// emit syntax tree node associated with production
					// pointer-type: void '*'

					s += m_void.Emit (depth - 1);
					s += " ";
					s += m_mul_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule pointer-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "pointer_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_pointer_type_1:
					// emit syntax tree node associated with production
					// pointer-type: unmanaged-type '*'

					s += m_unmanaged_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "mul_op";
				break;
				case production_kind.g_pointer_type_2:
					// emit syntax tree node associated with production
					// pointer-type: void '*'

					s += "void";
					s += ' ';
					s += "mul_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule pointer-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule pointer-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			pointer_type.production_kind kind = (pointer_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case pointer_type.production_kind.g_pointer_type_1:
					// traverse syntax tree node associated with production
					// pointer-type: unmanaged-type '*'

						m_unmanaged_type.Visit (visitor, appData);
						m_mul_op.Visit (visitor, appData);
				break;
				case pointer_type.production_kind.g_pointer_type_2:
					// traverse syntax tree node associated with production
					// pointer-type: void '*'

						m_void.Visit (visitor, appData);
						m_mul_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unmanaged_type?.reparent (this);
			m_mul_op?.reparent (this);
			m_void?.reparent (this);
		}

		//
		// initialize object associated with syntax rule pointer-type
		//

		public void _init ()
		{
			m_unmanaged_type = null;
			m_mul_op = null;
			m_void = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule pointer-type

		// counter of all nodes associated with syntax rule pointer-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule pointer-type
		[DataMember (Name = "m_unmanaged_type")] public unmanaged_type m_unmanaged_type { get; private set; }
		[DataMember (Name = "m_mul_op")] public SyntaxTreeToken m_mul_op { get; private set; }
		[DataMember (Name = "m_void")] public SyntaxTreeToken m_void { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule pointer-type

		// delegate function (callback) prototype associated with syntax rule pointer-type
		public delegate bool pointer_type_Callback (SyntaxTreeCallbackReason reason, pointer_type.production_kind kind, pointer_type p_pointer_type);

		// event associated with syntax rule pointer-type
		public event pointer_type_Callback pointer_type_Event;

		// event trigger associated with syntax rule pointer-type
		public bool Raise_pointer_type_Event (SyntaxTreeCallbackReason reason, pointer_type.production_kind kind, pointer_type p_pointer_type)
		{
			bool? status = pointer_type_Event?.Invoke (reason, kind, p_pointer_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule pointer-type
		//
		// traverse syntax tree node associated with any production of syntax rule pointer-type
		//

		public void Traverse (pointer_type p_pointer_type)
		{
			if (p_pointer_type.isLocked())
				return;
			p_pointer_type.dolock();
			pointer_type.production_kind kind = (pointer_type.production_kind) p_pointer_type.kind;
			p_pointer_type.turn_reset ();
			if (Raise_pointer_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_pointer_type))
			switch (kind)
			{
				case pointer_type.production_kind.g_pointer_type_1:
					// traverse syntax tree node associated with production
					// pointer-type: unmanaged-type '*'

					if (Raise_pointer_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_type))
						Traverse (p_pointer_type.m_unmanaged_type);
					p_pointer_type.turn_inc ();
					Raise_pointer_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pointer_type);
				break;
				case pointer_type.production_kind.g_pointer_type_2:
					// traverse syntax tree node associated with production
					// pointer-type: void '*'

				break;
			}
			Raise_pointer_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_pointer_type);
			p_pointer_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule pointer-type
		//

		public void TraverseCommon (pointer_type p_pointer_type)
		{
			pointer_type.production_kind kind = (pointer_type.production_kind) p_pointer_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_pointer_type))
			switch (kind)
			{
				case pointer_type.production_kind.g_pointer_type_1:
					// traverse syntax tree node associated with production
					// pointer-type: unmanaged-type '*'

						TraverseCommon (p_pointer_type.m_unmanaged_type);
						TraverseCommon (p_pointer_type.m_mul_op);
				break;
				case pointer_type.production_kind.g_pointer_type_2:
					// traverse syntax tree node associated with production
					// pointer-type: void '*'

						TraverseCommon (p_pointer_type.m_void);
						TraverseCommon (p_pointer_type.m_mul_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_pointer_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule pointer-type

		//
		// create syntax tree node associated with production
		// pointer-type: unmanaged-type '*'

		//

		public pointer_type pointer_type_1 (unmanaged_type p_unmanaged_type, SyntaxTreeToken p_token)
		{
			pointer_type p_pointer_type_ref = new pointer_type(p_unmanaged_type, p_token);
			p_unmanaged_type.parent = p_pointer_type_ref;
			p_token.parent = p_pointer_type_ref;
			Raise_pointer_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pointer_type.production_kind.g_pointer_type_1, p_pointer_type_ref);
			return p_pointer_type_ref;
		}

		//
		// create syntax tree node associated with production
		// pointer-type: void '*'

		//

		public pointer_type pointer_type_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			pointer_type p_pointer_type_ref = new pointer_type(p_token, p_token_1);
			p_token.parent = p_pointer_type_ref;
			p_token_1.parent = p_pointer_type_ref;
			Raise_pointer_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pointer_type.production_kind.g_pointer_type_2, p_pointer_type_ref);
			return p_pointer_type_ref;
		}
		#endregion
	};
}
