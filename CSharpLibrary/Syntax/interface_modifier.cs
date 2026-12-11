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
	// class associated with syntax rule interface-modifier
	//

	[DataContract]
	public class	interface_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-modifier
		{
			g_interface_modifier_1 = 1,	// new

			g_interface_modifier_2 = 2,	// public

			g_interface_modifier_3 = 3,	// protected

			g_interface_modifier_4 = 4,	// internal

			g_interface_modifier_5 = 5,	// private

			g_interface_modifier_6 = 6,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule interface-modifier

		// markers associated with production: interface-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: interface-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: interface-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: interface-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: interface-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: interface-modifier -> unsafe-modifier

		public enum production_marker_6 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule interface-modifier

		//
		// Constructor associated with the following production(s)
		// interface-modifier -> new

		// interface-modifier -> public

		// interface-modifier -> protected

		// interface-modifier -> internal

		// interface-modifier -> private

		//

		public interface_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._interface_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_interface_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_interface_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_interface_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_interface_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_interface_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			default:
				{
					string[] args = new string[] { "interface_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// interface-modifier -> unsafe-modifier

		//

		public interface_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._interface_modifier_ID, (uint) production_kind.g_interface_modifier_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public interface_modifier () { }

		// Copy constructor

		public interface_modifier (interface_modifier p_interface_modifier) : base (p_interface_modifier.id, p_interface_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_modifier.appInfo;
			switch ((production_kind) p_interface_modifier.kind)
			{
				case production_kind.g_interface_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_interface_modifier.m_new != null) ? new SyntaxTreeToken (p_interface_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_interface_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_interface_modifier.m_public != null) ? new SyntaxTreeToken (p_interface_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_interface_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_interface_modifier.m_protected != null) ? new SyntaxTreeToken (p_interface_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_interface_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_interface_modifier.m_internal != null) ? new SyntaxTreeToken (p_interface_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_interface_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_interface_modifier.m_private != null) ? new SyntaxTreeToken (p_interface_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_interface_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_interface_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_interface_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-modifier

		// Content changing function(s) associated with production(s) of syntax rule interface-modifier

		//
		// Content changing function associated with following production(s)
		// interface-modifier -> new

		// interface-modifier -> public

		// interface-modifier -> protected

		// interface-modifier -> internal

		// interface-modifier -> private

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_interface_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_interface_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_interface_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_interface_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_interface_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			default:
				{
					string[] args = new string[] { "interface_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interface-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_modifier_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-modifier

		//
		// emit production tree node associated with any production of syntax rule interface-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_modifier_1:
					// emit syntax tree node associated with production
					// interface-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_interface_modifier_2:
					// emit syntax tree node associated with production
					// interface-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_interface_modifier_3:
					// emit syntax tree node associated with production
					// interface-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_interface_modifier_4:
					// emit syntax tree node associated with production
					// interface-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_interface_modifier_5:
					// emit syntax tree node associated with production
					// interface-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_interface_modifier_6:
					// emit syntax tree node associated with production
					// interface-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_modifier_1:
					// emit syntax tree node associated with production
					// interface-modifier: new

					s += "new";
				break;
				case production_kind.g_interface_modifier_2:
					// emit syntax tree node associated with production
					// interface-modifier: public

					s += "public";
				break;
				case production_kind.g_interface_modifier_3:
					// emit syntax tree node associated with production
					// interface-modifier: protected

					s += "protected";
				break;
				case production_kind.g_interface_modifier_4:
					// emit syntax tree node associated with production
					// interface-modifier: internal

					s += "internal";
				break;
				case production_kind.g_interface_modifier_5:
					// emit syntax tree node associated with production
					// interface-modifier: private

					s += "private";
				break;
				case production_kind.g_interface_modifier_6:
					// emit syntax tree node associated with production
					// interface-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_modifier.production_kind kind = (interface_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_modifier.production_kind.g_interface_modifier_1:
					// traverse syntax tree node associated with production
					// interface-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case interface_modifier.production_kind.g_interface_modifier_2:
					// traverse syntax tree node associated with production
					// interface-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case interface_modifier.production_kind.g_interface_modifier_3:
					// traverse syntax tree node associated with production
					// interface-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case interface_modifier.production_kind.g_interface_modifier_4:
					// traverse syntax tree node associated with production
					// interface-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case interface_modifier.production_kind.g_interface_modifier_5:
					// traverse syntax tree node associated with production
					// interface-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case interface_modifier.production_kind.g_interface_modifier_6:
					// traverse syntax tree node associated with production
					// interface-modifier: unsafe-modifier

						m_unsafe_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-modifier

		// counter of all nodes associated with syntax rule interface-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-modifier

		// delegate function (callback) prototype associated with syntax rule interface-modifier
		public delegate bool interface_modifier_Callback (SyntaxTreeCallbackReason reason, interface_modifier.production_kind kind, interface_modifier p_interface_modifier);

		// event associated with syntax rule interface-modifier
		public event interface_modifier_Callback interface_modifier_Event;

		// event trigger associated with syntax rule interface-modifier
		public bool Raise_interface_modifier_Event (SyntaxTreeCallbackReason reason, interface_modifier.production_kind kind, interface_modifier p_interface_modifier)
		{
			bool? status = interface_modifier_Event?.Invoke (reason, kind, p_interface_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifier
		//

		public void Traverse (interface_modifier p_interface_modifier)
		{
			if (p_interface_modifier.isLocked())
				return;
			p_interface_modifier.dolock();
			interface_modifier.production_kind kind = (interface_modifier.production_kind) p_interface_modifier.kind;
			p_interface_modifier.turn_reset ();
			if (Raise_interface_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_modifier))
			switch (kind)
			{
				case interface_modifier.production_kind.g_interface_modifier_1:
					// traverse syntax tree node associated with production
					// interface-modifier: new

				break;
				case interface_modifier.production_kind.g_interface_modifier_2:
					// traverse syntax tree node associated with production
					// interface-modifier: public

				break;
				case interface_modifier.production_kind.g_interface_modifier_3:
					// traverse syntax tree node associated with production
					// interface-modifier: protected

				break;
				case interface_modifier.production_kind.g_interface_modifier_4:
					// traverse syntax tree node associated with production
					// interface-modifier: internal

				break;
				case interface_modifier.production_kind.g_interface_modifier_5:
					// traverse syntax tree node associated with production
					// interface-modifier: private

				break;
				case interface_modifier.production_kind.g_interface_modifier_6:
					// traverse syntax tree node associated with production
					// interface-modifier: unsafe-modifier

					if (Raise_interface_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_modifier))
						Traverse (p_interface_modifier.m_unsafe_modifier);
					p_interface_modifier.turn_inc ();
					Raise_interface_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_modifier);
				break;
			}
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_modifier);
			p_interface_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-modifier
		//

		public void TraverseCommon (interface_modifier p_interface_modifier)
		{
			interface_modifier.production_kind kind = (interface_modifier.production_kind) p_interface_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_modifier))
			switch (kind)
			{
				case interface_modifier.production_kind.g_interface_modifier_1:
					// traverse syntax tree node associated with production
					// interface-modifier: new

						TraverseCommon (p_interface_modifier.m_new);
				break;
				case interface_modifier.production_kind.g_interface_modifier_2:
					// traverse syntax tree node associated with production
					// interface-modifier: public

						TraverseCommon (p_interface_modifier.m_public);
				break;
				case interface_modifier.production_kind.g_interface_modifier_3:
					// traverse syntax tree node associated with production
					// interface-modifier: protected

						TraverseCommon (p_interface_modifier.m_protected);
				break;
				case interface_modifier.production_kind.g_interface_modifier_4:
					// traverse syntax tree node associated with production
					// interface-modifier: internal

						TraverseCommon (p_interface_modifier.m_internal);
				break;
				case interface_modifier.production_kind.g_interface_modifier_5:
					// traverse syntax tree node associated with production
					// interface-modifier: private

						TraverseCommon (p_interface_modifier.m_private);
				break;
				case interface_modifier.production_kind.g_interface_modifier_6:
					// traverse syntax tree node associated with production
					// interface-modifier: unsafe-modifier

						TraverseCommon (p_interface_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-modifier

		//
		// create syntax tree node associated with production
		// interface-modifier: new

		//

		public interface_modifier interface_modifier_1 (SyntaxTreeToken p_token)
		{
			interface_modifier p_interface_modifier_ref = new interface_modifier(p_token, 1);
			p_token.parent = p_interface_modifier_ref;
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifier.production_kind.g_interface_modifier_1, p_interface_modifier_ref);
			return p_interface_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifier: public

		//

		public interface_modifier interface_modifier_2 (SyntaxTreeToken p_token)
		{
			interface_modifier p_interface_modifier_ref = new interface_modifier(p_token, 2);
			p_token.parent = p_interface_modifier_ref;
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifier.production_kind.g_interface_modifier_2, p_interface_modifier_ref);
			return p_interface_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifier: protected

		//

		public interface_modifier interface_modifier_3 (SyntaxTreeToken p_token)
		{
			interface_modifier p_interface_modifier_ref = new interface_modifier(p_token, 3);
			p_token.parent = p_interface_modifier_ref;
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifier.production_kind.g_interface_modifier_3, p_interface_modifier_ref);
			return p_interface_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifier: internal

		//

		public interface_modifier interface_modifier_4 (SyntaxTreeToken p_token)
		{
			interface_modifier p_interface_modifier_ref = new interface_modifier(p_token, 4);
			p_token.parent = p_interface_modifier_ref;
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifier.production_kind.g_interface_modifier_4, p_interface_modifier_ref);
			return p_interface_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifier: private

		//

		public interface_modifier interface_modifier_5 (SyntaxTreeToken p_token)
		{
			interface_modifier p_interface_modifier_ref = new interface_modifier(p_token, 5);
			p_token.parent = p_interface_modifier_ref;
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifier.production_kind.g_interface_modifier_5, p_interface_modifier_ref);
			return p_interface_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// interface-modifier: unsafe-modifier

		//

		public interface_modifier interface_modifier_6 (unsafe_modifier p_unsafe_modifier)
		{
			interface_modifier p_interface_modifier_ref = new interface_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_interface_modifier_ref;
			Raise_interface_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_modifier.production_kind.g_interface_modifier_6, p_interface_modifier_ref);
			return p_interface_modifier_ref;
		}
		#endregion
	};
}
