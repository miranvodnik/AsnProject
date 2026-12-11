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
	// class associated with syntax rule class-modifier
	//

	[DataContract]
	public class	class_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule class-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule class-modifier
		{
			g_class_modifier_1 = 1,	// new

			g_class_modifier_2 = 2,	// public

			g_class_modifier_3 = 3,	// protected

			g_class_modifier_4 = 4,	// internal

			g_class_modifier_5 = 5,	// private

			g_class_modifier_6 = 6,	// abstract

			g_class_modifier_7 = 7,	// sealed

			g_class_modifier_8 = 8,	// static

			g_class_modifier_9 = 9,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule class-modifier

		// markers associated with production: class-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> abstract

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> sealed

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> static

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: class-modifier -> unsafe-modifier

		public enum production_marker_9 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule class-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule class-modifier

		//
		// Constructor associated with the following production(s)
		// class-modifier -> new

		// class-modifier -> public

		// class-modifier -> protected

		// class-modifier -> internal

		// class-modifier -> private

		// class-modifier -> abstract

		// class-modifier -> sealed

		// class-modifier -> static

		//

		public class_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._class_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_class_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_class_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_class_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_class_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_class_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			case production_kind.g_class_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_abstract = p_token;
				break;
			case production_kind.g_class_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sealed = p_token;
				break;
			case production_kind.g_class_modifier_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_static = p_token;
				break;
			default:
				{
					string[] args = new string[] { "class_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// class-modifier -> unsafe-modifier

		//

		public class_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._class_modifier_ID, (uint) production_kind.g_class_modifier_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public class_modifier () { }

		// Copy constructor

		public class_modifier (class_modifier p_class_modifier) : base (p_class_modifier.id, p_class_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_class_modifier.appInfo;
			switch ((production_kind) p_class_modifier.kind)
			{
				case production_kind.g_class_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_class_modifier.m_new != null) ? new SyntaxTreeToken (p_class_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_class_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_class_modifier.m_public != null) ? new SyntaxTreeToken (p_class_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_class_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_class_modifier.m_protected != null) ? new SyntaxTreeToken (p_class_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_class_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_class_modifier.m_internal != null) ? new SyntaxTreeToken (p_class_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_class_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_class_modifier.m_private != null) ? new SyntaxTreeToken (p_class_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_class_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_abstract = (p_class_modifier.m_abstract != null) ? new SyntaxTreeToken (p_class_modifier.m_abstract) : null) != null) m_abstract.parent = this;
					break;
				case production_kind.g_class_modifier_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sealed = (p_class_modifier.m_sealed != null) ? new SyntaxTreeToken (p_class_modifier.m_sealed) : null) != null) m_sealed.parent = this;
					break;
				case production_kind.g_class_modifier_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_static = (p_class_modifier.m_static != null) ? new SyntaxTreeToken (p_class_modifier.m_static) : null) != null) m_static.parent = this;
					break;
				case production_kind.g_class_modifier_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_class_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_class_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "class_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new class_modifier (this); }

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
			m_abstract?.Dispose ();
			m_sealed?.Dispose ();
			m_static?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule class-modifier

		// Content changing function(s) associated with production(s) of syntax rule class-modifier

		//
		// Content changing function associated with following production(s)
		// class-modifier -> new

		// class-modifier -> public

		// class-modifier -> protected

		// class-modifier -> internal

		// class-modifier -> private

		// class-modifier -> abstract

		// class-modifier -> sealed

		// class-modifier -> static

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_class_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_class_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_class_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_class_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_class_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			case production_kind.g_class_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_abstract = p_token;
				break;
			case production_kind.g_class_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sealed = p_token;
				break;
			case production_kind.g_class_modifier_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_static = p_token;
				break;
			default:
				{
					string[] args = new string[] { "class_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// class-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_class_modifier_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule class-modifier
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
				(m_abstract != null) && m_abstract.checkInclusion (element) ||
				(m_sealed != null) && m_sealed.checkInclusion (element) ||
				(m_static != null) && m_static.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule class-modifier

		//
		// emit production tree node associated with any production of syntax rule class-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_class_modifier_1:
					// emit syntax tree node associated with production
					// class-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_2:
					// emit syntax tree node associated with production
					// class-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_3:
					// emit syntax tree node associated with production
					// class-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_4:
					// emit syntax tree node associated with production
					// class-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_5:
					// emit syntax tree node associated with production
					// class-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_6:
					// emit syntax tree node associated with production
					// class-modifier: abstract

					s += m_abstract.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_7:
					// emit syntax tree node associated with production
					// class-modifier: sealed

					s += m_sealed.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_8:
					// emit syntax tree node associated with production
					// class-modifier: static

					s += m_static.Emit (depth - 1);
				break;
				case production_kind.g_class_modifier_9:
					// emit syntax tree node associated with production
					// class-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule class-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "class_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_class_modifier_1:
					// emit syntax tree node associated with production
					// class-modifier: new

					s += "new";
				break;
				case production_kind.g_class_modifier_2:
					// emit syntax tree node associated with production
					// class-modifier: public

					s += "public";
				break;
				case production_kind.g_class_modifier_3:
					// emit syntax tree node associated with production
					// class-modifier: protected

					s += "protected";
				break;
				case production_kind.g_class_modifier_4:
					// emit syntax tree node associated with production
					// class-modifier: internal

					s += "internal";
				break;
				case production_kind.g_class_modifier_5:
					// emit syntax tree node associated with production
					// class-modifier: private

					s += "private";
				break;
				case production_kind.g_class_modifier_6:
					// emit syntax tree node associated with production
					// class-modifier: abstract

					s += "abstract";
				break;
				case production_kind.g_class_modifier_7:
					// emit syntax tree node associated with production
					// class-modifier: sealed

					s += "sealed";
				break;
				case production_kind.g_class_modifier_8:
					// emit syntax tree node associated with production
					// class-modifier: static

					s += "static";
				break;
				case production_kind.g_class_modifier_9:
					// emit syntax tree node associated with production
					// class-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule class-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule class-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			class_modifier.production_kind kind = (class_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case class_modifier.production_kind.g_class_modifier_1:
					// traverse syntax tree node associated with production
					// class-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_2:
					// traverse syntax tree node associated with production
					// class-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_3:
					// traverse syntax tree node associated with production
					// class-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_4:
					// traverse syntax tree node associated with production
					// class-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_5:
					// traverse syntax tree node associated with production
					// class-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_6:
					// traverse syntax tree node associated with production
					// class-modifier: abstract

						m_abstract.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_7:
					// traverse syntax tree node associated with production
					// class-modifier: sealed

						m_sealed.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_8:
					// traverse syntax tree node associated with production
					// class-modifier: static

						m_static.Visit (visitor, appData);
				break;
				case class_modifier.production_kind.g_class_modifier_9:
					// traverse syntax tree node associated with production
					// class-modifier: unsafe-modifier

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
			m_abstract?.reparent (this);
			m_sealed?.reparent (this);
			m_static?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule class-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_abstract = null;
			m_sealed = null;
			m_static = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule class-modifier

		// counter of all nodes associated with syntax rule class-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule class-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_abstract")] public SyntaxTreeToken m_abstract { get; private set; }
		[DataMember (Name = "m_sealed")] public SyntaxTreeToken m_sealed { get; private set; }
		[DataMember (Name = "m_static")] public SyntaxTreeToken m_static { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule class-modifier

		// delegate function (callback) prototype associated with syntax rule class-modifier
		public delegate bool class_modifier_Callback (SyntaxTreeCallbackReason reason, class_modifier.production_kind kind, class_modifier p_class_modifier);

		// event associated with syntax rule class-modifier
		public event class_modifier_Callback class_modifier_Event;

		// event trigger associated with syntax rule class-modifier
		public bool Raise_class_modifier_Event (SyntaxTreeCallbackReason reason, class_modifier.production_kind kind, class_modifier p_class_modifier)
		{
			bool? status = class_modifier_Event?.Invoke (reason, kind, p_class_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule class-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule class-modifier
		//

		public void Traverse (class_modifier p_class_modifier)
		{
			if (p_class_modifier.isLocked())
				return;
			p_class_modifier.dolock();
			class_modifier.production_kind kind = (class_modifier.production_kind) p_class_modifier.kind;
			p_class_modifier.turn_reset ();
			if (Raise_class_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_class_modifier))
			switch (kind)
			{
				case class_modifier.production_kind.g_class_modifier_1:
					// traverse syntax tree node associated with production
					// class-modifier: new

				break;
				case class_modifier.production_kind.g_class_modifier_2:
					// traverse syntax tree node associated with production
					// class-modifier: public

				break;
				case class_modifier.production_kind.g_class_modifier_3:
					// traverse syntax tree node associated with production
					// class-modifier: protected

				break;
				case class_modifier.production_kind.g_class_modifier_4:
					// traverse syntax tree node associated with production
					// class-modifier: internal

				break;
				case class_modifier.production_kind.g_class_modifier_5:
					// traverse syntax tree node associated with production
					// class-modifier: private

				break;
				case class_modifier.production_kind.g_class_modifier_6:
					// traverse syntax tree node associated with production
					// class-modifier: abstract

				break;
				case class_modifier.production_kind.g_class_modifier_7:
					// traverse syntax tree node associated with production
					// class-modifier: sealed

				break;
				case class_modifier.production_kind.g_class_modifier_8:
					// traverse syntax tree node associated with production
					// class-modifier: static

				break;
				case class_modifier.production_kind.g_class_modifier_9:
					// traverse syntax tree node associated with production
					// class-modifier: unsafe-modifier

					if (Raise_class_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_modifier))
						Traverse (p_class_modifier.m_unsafe_modifier);
					p_class_modifier.turn_inc ();
					Raise_class_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_class_modifier);
				break;
			}
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_class_modifier);
			p_class_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule class-modifier
		//

		public void TraverseCommon (class_modifier p_class_modifier)
		{
			class_modifier.production_kind kind = (class_modifier.production_kind) p_class_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_class_modifier))
			switch (kind)
			{
				case class_modifier.production_kind.g_class_modifier_1:
					// traverse syntax tree node associated with production
					// class-modifier: new

						TraverseCommon (p_class_modifier.m_new);
				break;
				case class_modifier.production_kind.g_class_modifier_2:
					// traverse syntax tree node associated with production
					// class-modifier: public

						TraverseCommon (p_class_modifier.m_public);
				break;
				case class_modifier.production_kind.g_class_modifier_3:
					// traverse syntax tree node associated with production
					// class-modifier: protected

						TraverseCommon (p_class_modifier.m_protected);
				break;
				case class_modifier.production_kind.g_class_modifier_4:
					// traverse syntax tree node associated with production
					// class-modifier: internal

						TraverseCommon (p_class_modifier.m_internal);
				break;
				case class_modifier.production_kind.g_class_modifier_5:
					// traverse syntax tree node associated with production
					// class-modifier: private

						TraverseCommon (p_class_modifier.m_private);
				break;
				case class_modifier.production_kind.g_class_modifier_6:
					// traverse syntax tree node associated with production
					// class-modifier: abstract

						TraverseCommon (p_class_modifier.m_abstract);
				break;
				case class_modifier.production_kind.g_class_modifier_7:
					// traverse syntax tree node associated with production
					// class-modifier: sealed

						TraverseCommon (p_class_modifier.m_sealed);
				break;
				case class_modifier.production_kind.g_class_modifier_8:
					// traverse syntax tree node associated with production
					// class-modifier: static

						TraverseCommon (p_class_modifier.m_static);
				break;
				case class_modifier.production_kind.g_class_modifier_9:
					// traverse syntax tree node associated with production
					// class-modifier: unsafe-modifier

						TraverseCommon (p_class_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_class_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule class-modifier

		//
		// create syntax tree node associated with production
		// class-modifier: new

		//

		public class_modifier class_modifier_1 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 1);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_1, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: public

		//

		public class_modifier class_modifier_2 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 2);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_2, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: protected

		//

		public class_modifier class_modifier_3 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 3);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_3, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: internal

		//

		public class_modifier class_modifier_4 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 4);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_4, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: private

		//

		public class_modifier class_modifier_5 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 5);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_5, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: abstract

		//

		public class_modifier class_modifier_6 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 6);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_6, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: sealed

		//

		public class_modifier class_modifier_7 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 7);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_7, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: static

		//

		public class_modifier class_modifier_8 (SyntaxTreeToken p_token)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_token, 8);
			p_token.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_8, p_class_modifier_ref);
			return p_class_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// class-modifier: unsafe-modifier

		//

		public class_modifier class_modifier_9 (unsafe_modifier p_unsafe_modifier)
		{
			class_modifier p_class_modifier_ref = new class_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_class_modifier_ref;
			Raise_class_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, class_modifier.production_kind.g_class_modifier_9, p_class_modifier_ref);
			return p_class_modifier_ref;
		}
		#endregion
	};
}
