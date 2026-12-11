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
	// class associated with syntax rule unmanaged-type-optional
	//

	[DataContract]
	public class	unmanaged_type_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unmanaged-type-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unmanaged-type-optional
		{
			g_unmanaged_type_optional_1 = 1,	// %empty

			g_unmanaged_type_optional_2 = 2,	// unmanaged-type

		};
		#endregion
		#region production markers associated with the syntax rule unmanaged-type-optional

		// markers associated with production: unmanaged-type-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: unmanaged-type-optional -> unmanaged-type

		public enum production_marker_2 : ushort
		{
			m_unmanaged_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unmanaged-type-optional

		// Constructor declaration(s) associated with production(s) of syntax rule unmanaged-type-optional

		//
		// Constructor associated with the following production(s)
		// unmanaged-type-optional -> %empty

		//

		public unmanaged_type_optional () : base ((uint) ProductionID._unmanaged_type_optional_ID, (uint) production_kind.g_unmanaged_type_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// unmanaged-type-optional -> unmanaged-type

		//

		public unmanaged_type_optional (unmanaged_type p_unmanaged_type) : base ((uint) ProductionID._unmanaged_type_optional_ID, (uint) production_kind.g_unmanaged_type_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unmanaged_type = p_unmanaged_type;
		}

		// Copy constructor

		public unmanaged_type_optional (unmanaged_type_optional p_unmanaged_type_optional) : base (p_unmanaged_type_optional.id, p_unmanaged_type_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unmanaged_type_optional.appInfo;
			switch ((production_kind) p_unmanaged_type_optional.kind)
			{
				case production_kind.g_unmanaged_type_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_unmanaged_type_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unmanaged_type = (p_unmanaged_type_optional.m_unmanaged_type != null) ? new unmanaged_type (p_unmanaged_type_optional.m_unmanaged_type) : null) != null) m_unmanaged_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unmanaged_type_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unmanaged_type_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unmanaged_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unmanaged-type-optional

		// Content changing function(s) associated with production(s) of syntax rule unmanaged-type-optional

		//
		// Content changing function associated with following production(s)
		// unmanaged-type-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_unmanaged_type_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// unmanaged-type-optional -> unmanaged-type

		//

		public void change(unmanaged_type p_unmanaged_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_unmanaged_type_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unmanaged_type = p_unmanaged_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unmanaged-type-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unmanaged_type != null) && m_unmanaged_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unmanaged-type-optional

		//
		// emit production tree node associated with any production of syntax rule unmanaged-type-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unmanaged_type_optional_1:
					// emit syntax tree node associated with production
					// unmanaged-type-optional: %empty

				break;
				case production_kind.g_unmanaged_type_optional_2:
					// emit syntax tree node associated with production
					// unmanaged-type-optional: unmanaged-type

					s += m_unmanaged_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unmanaged-type-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unmanaged_type_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unmanaged_type_optional_1:
					// emit syntax tree node associated with production
					// unmanaged-type-optional: %empty

				break;
				case production_kind.g_unmanaged_type_optional_2:
					// emit syntax tree node associated with production
					// unmanaged-type-optional: unmanaged-type

					s += m_unmanaged_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unmanaged-type-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unmanaged-type-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unmanaged_type_optional.production_kind kind = (unmanaged_type_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unmanaged_type_optional.production_kind.g_unmanaged_type_optional_1:
					// traverse syntax tree node associated with production
					// unmanaged-type-optional: %empty

				break;
				case unmanaged_type_optional.production_kind.g_unmanaged_type_optional_2:
					// traverse syntax tree node associated with production
					// unmanaged-type-optional: unmanaged-type

						m_unmanaged_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unmanaged_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unmanaged-type-optional
		//

		public void _init ()
		{
			m_unmanaged_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unmanaged-type-optional

		// counter of all nodes associated with syntax rule unmanaged-type-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unmanaged-type-optional
		[DataMember (Name = "m_unmanaged_type")] public unmanaged_type m_unmanaged_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unmanaged-type-optional

		// delegate function (callback) prototype associated with syntax rule unmanaged-type-optional
		public delegate bool unmanaged_type_optional_Callback (SyntaxTreeCallbackReason reason, unmanaged_type_optional.production_kind kind, unmanaged_type_optional p_unmanaged_type_optional);

		// event associated with syntax rule unmanaged-type-optional
		public event unmanaged_type_optional_Callback unmanaged_type_optional_Event;

		// event trigger associated with syntax rule unmanaged-type-optional
		public bool Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason reason, unmanaged_type_optional.production_kind kind, unmanaged_type_optional p_unmanaged_type_optional)
		{
			bool? status = unmanaged_type_optional_Event?.Invoke (reason, kind, p_unmanaged_type_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unmanaged-type-optional
		//
		// traverse syntax tree node associated with any production of syntax rule unmanaged-type-optional
		//

		public void Traverse (unmanaged_type_optional p_unmanaged_type_optional)
		{
			if (p_unmanaged_type_optional.isLocked())
				return;
			p_unmanaged_type_optional.dolock();
			unmanaged_type_optional.production_kind kind = (unmanaged_type_optional.production_kind) p_unmanaged_type_optional.kind;
			p_unmanaged_type_optional.turn_reset ();
			if (Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unmanaged_type_optional))
			switch (kind)
			{
				case unmanaged_type_optional.production_kind.g_unmanaged_type_optional_1:
					// traverse syntax tree node associated with production
					// unmanaged-type-optional: %empty

				break;
				case unmanaged_type_optional.production_kind.g_unmanaged_type_optional_2:
					// traverse syntax tree node associated with production
					// unmanaged-type-optional: unmanaged-type

					if (Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unmanaged_type_optional))
						Traverse (p_unmanaged_type_optional.m_unmanaged_type);
					p_unmanaged_type_optional.turn_inc ();
					Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unmanaged_type_optional);
				break;
			}
			Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unmanaged_type_optional);
			p_unmanaged_type_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unmanaged-type-optional
		//

		public void TraverseCommon (unmanaged_type_optional p_unmanaged_type_optional)
		{
			unmanaged_type_optional.production_kind kind = (unmanaged_type_optional.production_kind) p_unmanaged_type_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unmanaged_type_optional))
			switch (kind)
			{
				case unmanaged_type_optional.production_kind.g_unmanaged_type_optional_1:
					// traverse syntax tree node associated with production
					// unmanaged-type-optional: %empty

				break;
				case unmanaged_type_optional.production_kind.g_unmanaged_type_optional_2:
					// traverse syntax tree node associated with production
					// unmanaged-type-optional: unmanaged-type

						TraverseCommon (p_unmanaged_type_optional.m_unmanaged_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unmanaged_type_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unmanaged-type-optional

		//
		// create syntax tree node associated with production
		// unmanaged-type-optional: %empty

		//

		public unmanaged_type_optional unmanaged_type_optional_1 ()
		{
			unmanaged_type_optional p_unmanaged_type_optional_ref = new unmanaged_type_optional();
			Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unmanaged_type_optional.production_kind.g_unmanaged_type_optional_1, p_unmanaged_type_optional_ref);
			return p_unmanaged_type_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// unmanaged-type-optional: unmanaged-type

		//

		public unmanaged_type_optional unmanaged_type_optional_2 (unmanaged_type p_unmanaged_type)
		{
			unmanaged_type_optional p_unmanaged_type_optional_ref = new unmanaged_type_optional(p_unmanaged_type);
			p_unmanaged_type.parent = p_unmanaged_type_optional_ref;
			Raise_unmanaged_type_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unmanaged_type_optional.production_kind.g_unmanaged_type_optional_2, p_unmanaged_type_optional_ref);
			return p_unmanaged_type_optional_ref;
		}
		#endregion
	};
}
